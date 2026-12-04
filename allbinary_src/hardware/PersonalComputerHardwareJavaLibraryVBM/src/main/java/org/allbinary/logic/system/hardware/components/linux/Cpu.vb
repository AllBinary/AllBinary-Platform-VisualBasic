' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class Cpu
        Implements CpuInterface, HardwareComponentInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_CPUFILE As String
        Public f_cpuHashMap As HashMap

        Private Sub jfields_Cpu()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_CPUFILE = "/proc/cpuinfo"
        End Sub
    

        Public Sub New(ByVal filePath As String)
            Me.jfields_Cpu()
        Me.init(filePath)
        End Sub
    

        Public Sub New()
            Me.jfields_Cpu()
        Me.init(Me.f_CPUFILE)
        End Sub
    

        Public Overloads Sub init(ByVal filePath As String)
        Dim lineNumberReader As LineNumberReader = Nothing
        Try
            Me.init(lineNumberReader, filePath)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OS) Then
                Me.f_logUtil.put(JR.toString(New StringMaker().append("Cpu Data: ").append(JR.toString(Me))), Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub init(ByVal lineNumberReader As LineNumberReader, ByVal filePath As String)
        Try
            Dim fileReader As FileReader = New FileReader(filePath)
            lineNumberReader = New LineNumberReader(fileReader)
            Me.f_cpuHashMap = StdUtil.getInstance().createHashMap()
            If lineNumberReader Is Nothing Then
                Dim fileVector As BasicArrayList = SubDirectory.getInstance().search(filePath, AbFile.createAbFile(FilePathData.getInstance().f_PATH_START))
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OS) Then
                    Me.f_logUtil.putF(JR.toString(New StringMaker().append("Cpu File BasicArrayList Size: ").appendint(fileVector.size())), Me, Me.f_commonStrings.f_CONSTRUCTOR)
                End If
                If Not (fileVector.isEmpty()) Then
                    Dim file_ As AbFile = CType(fileVector.[get](0), AbFile)
                    lineNumberReader = New LineNumberReader(New FileReader(file_.getPath()))
                End If
            End If
            If lineNumberReader IsNot Nothing Then
                Dim nextLine As String = lineNumberReader.readLine()
                Do While nextLine IsNot Nothing
                    Dim index As Integer = JString.indexOf(nextLine, ":"c)
                    If index >= 0 Then
                        Dim key As String = JString.substring(nextLine, 0, index)
                        Dim valueIndex As Integer = index + 1
                        Dim value As String = JString.substring(nextLine, valueIndex, JString.length(nextLine))
                        If JString.indexOf(key, JR.toString(CpuInfo.f_PROCESSOR)) >= 0 Then
                        Me.f_cpuHashMap.put(CpuInfo.f_PROCESSOR, value)
                        End If
                        If JString.indexOf(key, JR.toString(CpuInfo.f_VENDORID)) >= 0 Then
                        Me.f_cpuHashMap.put(CpuInfo.f_VENDORID, value)
                        End If
                        If JString.indexOf(key, JR.toString(CpuInfo.f_CPUFAMILY)) >= 0 Then
                        Me.f_cpuHashMap.put(CpuInfo.f_CPUFAMILY, value)
                        End If
                        If JString.indexOf(key, JR.toString(CpuInfo.f_MODEL)) >= 0 Then
                        Me.f_cpuHashMap.put(CpuInfo.f_MODEL, value)
                        End If
                        If JString.indexOf(key, JR.toString(CpuInfo.f_MODELNAME)) >= 0 Then
                        Me.f_cpuHashMap.put(CpuInfo.f_MODELNAME, value)
                        End If
                        If JString.indexOf(key, JR.toString(CpuInfo.f_STEPPING)) >= 0 Then
                        Me.f_cpuHashMap.put(CpuInfo.f_STEPPING, value)
                        End If
                        If JString.indexOf(key, JR.toString(CpuInfo.f_CPUMHZ)) >= 0 Then
                        Me.f_cpuHashMap.put(CpuInfo.f_CPUMHZ, value)
                        End If
                        If JString.indexOf(key, JR.toString(CpuInfo.f_CACHESIZE)) >= 0 Then
                        Me.f_cpuHashMap.put(CpuInfo.f_CACHESIZE, value)
                        End If
                    End If
                    nextLine = lineNumberReader.readLine()
                jcontinue1:
                Loop
                jbreak1:
            End If
        Finally
            If lineNumberReader IsNot Nothing Then
            lineNumberReader.close()
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getProcessor() As String
        Return CType(Me.f_cpuHashMap.[get](CpuInfo.f_PROCESSOR), String)
        End Function
    

        Public Overridable Overloads Function getVendorId() As String
        Return CType(Me.f_cpuHashMap.[get](CpuInfo.f_VENDORID), String)
        End Function
    

        Public Overridable Overloads Function getCpuFamily() As String
        Return CType(Me.f_cpuHashMap.[get](CpuInfo.f_CPUFAMILY), String)
        End Function
    

        Public Overridable Overloads Function getModel() As String
        Return CType(Me.f_cpuHashMap.[get](CpuInfo.f_MODEL), String)
        End Function
    

        Public Overridable Overloads Function getModelName() As String
        Return CType(Me.f_cpuHashMap.[get](CpuInfo.f_MODELNAME), String)
        End Function
    

        Public Overridable Overloads Function getStepping() As String
        Return CType(Me.f_cpuHashMap.[get](CpuInfo.f_STEPPING), String)
        End Function
    

        Public Overridable Overloads Function getCpuSpeed() As String
        Return CType(Me.f_cpuHashMap.[get](CpuInfo.f_CPUMHZ), String)
        End Function
    

        Public Overridable Overloads Function getCacheSize() As String
        Return CType(Me.f_cpuHashMap.[get](CpuInfo.f_CACHESIZE), String)
        End Function
    

        Public Overridable Overloads Function compareTo(ByVal cpuInterface_ As CpuInterface) As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function compareTo(ByVal componentInterface As HardwareComponentInterface) As Boolean
        Return True
        End Function
    

        Public Overrides Function ToString() As String
        Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim stringMaker_ As StringMaker = New StringMaker()
        stringMaker_.append(JR.toString(CpuInfo.f_PROCESSOR)).append(commonLabels_.f_COLON_SEP).append(Me.getProcessor())
        stringMaker_.append(commonSeps_.f_NEW_LINE)
        stringMaker_.append(JR.toString(CpuInfo.f_VENDORID)).append(commonLabels_.f_COLON_SEP).append(Me.getVendorId())
        stringMaker_.append(commonSeps_.f_NEW_LINE)
        stringMaker_.append(JR.toString(CpuInfo.f_CPUFAMILY)).append(commonLabels_.f_COLON_SEP).append(Me.getCpuFamily())
        stringMaker_.append(commonSeps_.f_NEW_LINE)
        stringMaker_.append(JR.toString(CpuInfo.f_MODEL)).append(commonLabels_.f_COLON_SEP).append(Me.getModel())
        stringMaker_.append(commonSeps_.f_NEW_LINE)
        stringMaker_.append(JR.toString(CpuInfo.f_MODELNAME)).append(commonLabels_.f_COLON_SEP).append(Me.getModelName())
        stringMaker_.append(commonSeps_.f_NEW_LINE)
        stringMaker_.append(JR.toString(CpuInfo.f_STEPPING)).append(commonLabels_.f_COLON_SEP).append(Me.getStepping())
        stringMaker_.append(commonSeps_.f_NEW_LINE)
        stringMaker_.append(JR.toString(CpuInfo.f_CPUMHZ)).append(commonLabels_.f_COLON_SEP).append(Me.getCpuSpeed())
        stringMaker_.append(commonSeps_.f_NEW_LINE)
        stringMaker_.append(JR.toString(CpuInfo.f_CACHESIZE)).append(commonLabels_.f_COLON_SEP).append(Me.getCacheSize())
        Return JR.toString(stringMaker_)
        End Function

        Private Function jimpl_CpuInterface_getProcessor_1() As String Implements CpuInterface.getProcessor
            Return Me.getProcessor()
        End Function

        Private Function jimpl_CpuInterface_getVendorId_2() As String Implements CpuInterface.getVendorId
            Return Me.getVendorId()
        End Function

        Private Function jimpl_CpuInterface_getCpuFamily_3() As String Implements CpuInterface.getCpuFamily
            Return Me.getCpuFamily()
        End Function

        Private Function jimpl_CpuInterface_getModel_4() As String Implements CpuInterface.getModel
            Return Me.getModel()
        End Function

        Private Function jimpl_CpuInterface_getModelName_5() As String Implements CpuInterface.getModelName
            Return Me.getModelName()
        End Function

        Private Function jimpl_CpuInterface_getStepping_6() As String Implements CpuInterface.getStepping
            Return Me.getStepping()
        End Function

        Private Function jimpl_CpuInterface_getCpuSpeed_7() As String Implements CpuInterface.getCpuSpeed
            Return Me.getCpuSpeed()
        End Function

        Private Function jimpl_CpuInterface_getCacheSize_8() As String Implements CpuInterface.getCacheSize
            Return Me.getCacheSize()
        End Function

        Private Function jimpl_CpuInterface_compareTo_9(ByVal jp0 As CpuInterface) As Boolean Implements CpuInterface.compareTo
            Return Me.compareTo(jp0)
        End Function

        Private Function jimpl_HardwareComponentInterface_compareTo_1(ByVal jp0 As HardwareComponentInterface) As Boolean Implements HardwareComponentInterface.compareTo
            Return Me.compareTo(jp0)
        End Function
    End Class

End Namespace

