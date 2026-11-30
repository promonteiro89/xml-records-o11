// Regression coverage for the 2.0.1 hotfixes.  Deep XML is deliberately checked in a child process:
// StackOverflowException is fatal on .NET Framework and Mono.  C# 5.

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OutSystems.NssXmlRecords;
using XmlRecordsTestTypes;

public static class Hotfix201Tests
{
    public static void Run()
    {
        QuotedFormatSeparators();
        DeepElementText();
        AttributeOnlyDescendants();
        CultureAndNulls();
        IterationCleanup();
        NestedAttributeName();
        ErrorText();
    }

    private static void QuotedFormatSeparators()
    {
        RCDefaultXmlConfigRecord c = TD.Formats("dd'|'MM\"|\"yyyy HH:mm:ss", "", "");
        DateTime expected = XR.D(2024, 1, 15, 13, 45, 30);
        TestLog.Eq("quoted pipes in a configured date format write", "15|01|2024 13:45:30", WriteMomentOrError(expected, c));
        TestLog.Eq("quoted pipes in a configured date format read", expected,
            TD.TryReadDate("Moment", "15|01|2024 13:45:30", c));

        RCDefaultXmlConfigRecord escaped = TD.Formats("dd\\|MM\\|yyyy HH:mm:ss", "", "");
        TestLog.Eq("escaped pipes in a configured date format are not separators", "15|01|2024 13:45:30", WriteMomentOrError(expected, escaped));

        // dd'a\'|'MM: the backslash keeps the quote after it inside the literal, so the | is quoted too
        RCDefaultXmlConfigRecord escapedQuote = TD.Formats("dd'a\\'|'MM yyyy HH:mm:ss", "", "");
        // the write is compared unescaped: the source escapes the apostrophe, 1.6.17 writes it as it is
        TestLog.Eq("a backslash inside a quoted date format literal writes", "15a'|01 2024 13:45:30",
            WriteMomentOrError(expected, escapedQuote).Replace("&apos;", "'"));
        TestLog.Eq("a backslash inside a quoted date format literal reads", expected,
            TD.TryReadDate("Moment", "15a'|01 2024 13:45:30", escapedQuote));
    }

    // The written value, or the exception's description: a write that throws fails its check only.
    private static string WriteMomentOrError(DateTime value, RCDefaultXmlConfigRecord defaults)
    {
        string written = null;
        Exception failure = XR.Throws(delegate { written = TD.WriteMoment(value, defaults); });
        return failure == null ? written : TestLog.Describe(failure);
    }

    private static void DeepElementText()
    {
        ProcessStartInfo info = new ProcessStartInfo();
        string testAssembly = Assembly.GetEntryAssembly().Location;
        if (Environment.OSVersion.Platform == PlatformID.Win32NT)
        {
            info.FileName = testAssembly;
            info.Arguments = "--deep-xml-probe";
        }
        else
        {
            info.FileName = "mono";
            info.Arguments = "\"" + testAssembly + "\" --deep-xml-probe";
        }
        info.UseShellExecute = false;
        info.RedirectStandardOutput = true;
        info.RedirectStandardError = true;
        using (Process process = Process.Start(info))
        {
            // both streams are read while waiting, so neither a full pipe nor a hung child blocks the run
            Task<string> output = process.StandardOutput.ReadToEndAsync();
            Task<string> errors = process.StandardError.ReadToEndAsync();
            bool exited = process.WaitForExit(ProbeTimeoutMilliseconds);
            if (!exited)
            {
                try { process.Kill(); }
                catch (InvalidOperationException) { } // it ended after the wait
                catch (Win32Exception) { }            // it is already terminating
            }
            string stdout = output.Wait(10000) ? output.Result : "";
            string stderr = errors.Wait(10000) ? errors.Result : "";
            TestLog.Check("20,000 nested XML elements in Text do not overflow the process stack",
                exited && process.ExitCode == 0 && stdout.IndexOf("OK", StringComparison.Ordinal) >= 0,
                (exited ? "exit " + process.ExitCode : "no exit after " + ProbeTimeoutMilliseconds / 1000 + " s, killed")
                    + "; stdout " + TestLog.Lit(stdout) + "; stderr " + TestLog.Trunc(stderr, 200));
        }
    }

    private const int ProbeTimeoutMilliseconds = 120000;

    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);

    // Invoked before the normal test program starts, in a separate process with a request-sized stack.
    public static int DeepXmlProbe()
    {
        // on Windows a crash must end the process, not wait on an error dialog
        // (SEM_FAILCRITICALERRORS | SEM_NOGPFAULTERRORBOX)
        if (Environment.OSVersion.Platform == PlatformID.Win32NT) SetErrorMode(0x0001 | 0x0002);

        string xml = DeepTextXml(20000);
        string result = null;
        Exception failure = null;
        Thread t = new Thread(new ThreadStart(delegate
        {
            try
            {
                RLTestRecordList list = new RLTestRecordList();
                XR.FromXml(xml, list, XR.Zero());
                result = list.Length == 1 ? list[0].ssSTTest.ssAttribute1 : null;
            }
            catch (Exception ex) { failure = ex; }
        }), 512 * 1024);
        t.Start();
        t.Join();
        if (failure == null && result == "x") { Console.WriteLine("OK"); return 0; }
        Console.WriteLine(failure == null ? "wrong result" : TestLog.Describe(failure));
        return 1;
    }

    private static string DeepTextXml(int depth)
    {
        StringBuilder xml = new StringBuilder("<Test><Attribute1>");
        for (int i = 0; i < depth; i++) xml.Append("<a>");
        xml.Append("x");
        for (int i = 0; i < depth; i++) xml.Append("</a>");
        return xml.Append("</Attribute1></Test>").ToString();
    }

    private static void AttributeOnlyDescendants()
    {
        RCOrderRecord record = new RCOrderRecord(null);
        record.ssSTOrder.ssCustomer.ssSTCustomer.ssAttr_Code = "C9";
        RCAttributeXmlConfigRecord child = XR.Attr("Customer");
        child.ssSTAttributeXmlConfig.ssRecordMode = "C";
        RLRecordXmlConfigRecordList config = XR.Config(XR.Record("Order", null, null, child));
        string xml = XR.ToXml(record, config, XR.Defaults());
        TestLog.Check("ExcludeIfNull keeps a nested record whose only value is an XML attribute",
            xml.IndexOf("<Customer>", StringComparison.Ordinal) >= 0 && xml.IndexOf("<Customer Code=\"C9\"", StringComparison.Ordinal) >= 0, xml);

        RLOrderRecordList list = new RLOrderRecordList();
        list.Append(record);
        string listXml = XR.ListToXml(list, config, XR.Defaults(), true);
        TestLog.Check("ExcludeIfNull keeps an attribute-only nested record in a list", 
            listXml.IndexOf("<Customer Code=\"C9\"", StringComparison.Ordinal) >= 0, listXml);
    }

    private static void CultureAndNulls()
    {
        RCAllTypesRecord numbers = new RCAllTypesRecord(null);
        numbers.ssSTAllTypes.ssNumber = -5;
        numbers.ssSTAllTypes.ssBigNumber = -7;
        CultureInfo before = Thread.CurrentThread.CurrentCulture;
        CultureInfo minus = (CultureInfo)new CultureInfo("en-US").Clone();
        minus.NumberFormat.NegativeSign = "−";
        string xml = null;
        try { Thread.CurrentThread.CurrentCulture = minus; xml = XR.ToXml(numbers, TD.Compact()); }
        finally { Thread.CurrentThread.CurrentCulture = before; }
        TestLog.Check("Integer and Long Integer write with an invariant minus sign",
            TD.Element(xml, "Number") == "-5" && TD.Element(xml, "BigNumber") == "-7", xml);

        STAllTypesStructure parsed = default(STAllTypesStructure);
        Exception parseFailure = XR.Throws(delegate
        {
            parsed = TD.ReadAllTypes("<AllTypes><Number>−5</Number><BigNumber>−7</BigNumber></AllTypes>", XR.Defaults());
        });
        TestLog.Check("Integer and Long Integer read the earlier U+2212 minus sign", parseFailure == null && parsed.ssNumber == -5 && parsed.ssBigNumber == -7,
            parseFailure == null ? parsed.ssNumber + "," + parsed.ssBigNumber : TestLog.Describe(parseFailure));

        Exception dateFailure = null;
        XR.InCulture("ar-SA", delegate { dateFailure = XR.Throws(delegate { XR.ToXml(TD.AllTypes(), TD.WithoutBlob(), TD.Compact()); }); });
        TestLog.NoThrow("ar-SA writes records with dates outside its calendar", dateFailure);

        RCAllTypesRecord nullText = new RCAllTypesRecord(null);
        nullText.ssSTAllTypes.ssText = null;
        string nullXml = null;
        Exception nullFailure = XR.Throws(delegate { nullXml = XR.ToXml(nullText, TD.Compact()); });
        TestLog.Check("a null basic value is serialized as an empty string",
            nullFailure == null && TD.Element(nullXml, "Text") == "",
            nullFailure == null ? nullXml : TestLog.Describe(nullFailure));
    }

    private static void IterationCleanup()
    {
        RLRecordXmlConfigRecordList duplicateRecords = XR.Config(XR.Record("Test", null, null), XR.Record("Test", null, null));
        XR.Throws(delegate { XR.ToXml(TD.Test("a", "", "", ""), duplicateRecords, TD.Compact()); });
        TestLog.NoThrow("a RecordXmlConfig list is reusable after a failed iteration", XR.Throws(delegate
        {
            duplicateRecords.Reset(); duplicateRecords.StartIteration(); duplicateRecords.EndIteration();
        }));

        // the list the extension iterates is the one stored in the config list
        RLRecordXmlConfigRecordList withDuplicateAttributes = XR.Config(XR.Record("Order", null, null, XR.Attr("Number"), XR.Attr("Number")));
        RLAttributeXmlConfigRecordList duplicateAttributes = withDuplicateAttributes.Data[0].ssSTRecordXmlConfig.ssAttributesConfig;
        XR.Throws(delegate { XR.ToXml(TD.Order(), withDuplicateAttributes, TD.Compact()); });
        TestLog.NoThrow("an AttributeXmlConfig list is reusable after a failed iteration", XR.Throws(delegate
        {
            duplicateAttributes.Reset(); duplicateAttributes.StartIteration(); duplicateAttributes.EndIteration();
        }));

        // the caller's list: writing its first record fails on the culture name
        RCDefaultXmlConfigRecord badCulture = XR.Defaults();
        badCulture.ssSTDefaultXmlConfig.ssTypeDecimalCulture = "xx-INVALID";
        RLOrderRecordList orders = new RLOrderRecordList();
        orders.Append(TD.Order());
        XR.Throws(delegate { XR.ListToXml(orders, XR.NoConfig(), badCulture, false); });
        TestLog.NoThrow("a RecordList is reusable after RecordListToXml failed", XR.Throws(delegate
        {
            orders.Reset(); orders.StartIteration(); orders.EndIteration();
        }));
    }

    private static void NestedAttributeName()
    {
        RLOrderRecordList orders = new RLOrderRecordList();
        Exception ex = XR.Throws(delegate { XR.FromXml("<Order Customer=\"not-a-record\"/>", orders, XR.Defaults()); });
        TestLog.NoThrow("an XML attribute named like a nested record is ignored", ex);
        TestLog.Check("an XML attribute named like a nested record does not invent data", orders.Length == 1 && orders[0].ssSTOrder.ssCustomer.ssSTCustomer.ssName == "",
            ex == null ? TD.Show(orders) : TestLog.Describe(ex));
    }

    private static void ErrorText()
    {
        TestLog.Throws("RecordListToXml invalid input says serialize", XR.Throws(delegate
        {
            XR.ListToXml(TD.Test("a", "", "", ""), XR.NoConfig(), XR.Defaults(), false);
        }), typeof(ApplicationException), "type that you want to serialize.");
    }
}
