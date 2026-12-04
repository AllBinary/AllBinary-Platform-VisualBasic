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

    Public Class AndroidHardware
        Implements HardwareInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_componentInterfaceVector As BasicArrayList
        Public f_PROC_BUS_INPUT_DIRECTORY As String
        Public f_DEVICES As String
        Public f_MINHARDWARE As Integer

        Private Sub jfields_AndroidHardware()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_componentInterfaceVector = New BasicArrayListD()
            Me.f_PROC_BUS_INPUT_DIRECTORY = "/proc/bus/input/"
            Me.f_DEVICES = JR.str(Me.f_PROC_BUS_INPUT_DIRECTORY) & "devices/"
            Me.f_MINHARDWARE = 3
        End Sub
    

        Public Sub New()
            Me.jfields_AndroidHardware()
        Me.init(Me.f_DEVICES)
        Dim size As Integer = Me.f_componentInterfaceVector.size()
        If size < Me.f_MINHARDWARE Then
            Throw JR.toThrow(New JException("Not Enough Data For A Valid License On Linux"))
        End If
        End Sub
    

        Public Overloads Sub init(ByVal filePath As String)
        Dim lineNumberReader As Closeable = NullCloseable.f_NULL_CLOSEABLE
        Try
            lineNumberReader = Me.[get](filePath)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put("Hardware Data: " & JR.str(JR.toString(Me)), Me, Me.f_commonStrings.f_INIT, e)
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        Finally
            If lineNumberReader IsNot Nothing Then
                lineNumberReader.close()
            End If
        End Try
        End Sub
    

        Public Overloads Function [get](ByVal filePath As String) As LineNumberReader
        Me.f_componentInterfaceVector = New BasicArrayListD()
        Dim pciFile As FileReader = New FileReader(filePath)
        Dim lineNumberReader As LineNumberReader = New LineNumberReader(pciFile)
        Me.f_logUtil.putF("File Found", Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Dim nextLine As String = lineNumberReader.readLine()
        Do While nextLine IsNot Nothing
            nextLine = lineNumberReader.readLine()
            Me.f_componentInterfaceVector.add(New UnknownHardware(nextLine))
        jcontinue1:
        Loop
        jbreak1:
        Return lineNumberReader
        End Function
    

        Public Overridable Overloads Function getComponent(ByVal index As Integer) As HardwareComponentInterface
        Return CType(Me.f_componentInterfaceVector.[get](index), HardwareComponentInterface)
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuilder As StringMaker = New StringMaker()
        Dim size As Integer = Me.f_componentInterfaceVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim componentInterface As HardwareComponentInterface = CType(Me.f_componentInterfaceVector.[get](index), HardwareComponentInterface)
            stringBuilder.append(JR.toString(componentInterface))
            stringBuilder.append(CommonSeps.getInstance().f_NEW_LINE)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return JR.toString(stringBuilder)
        End Function
    

        Public Overridable Overloads Function compareTo(ByVal hardwareInterface_ As HardwareInterface) As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function difference(ByVal hardwareInterface_ As HardwareInterface) As ABHashtable
        Return StdUtil.getInstance().f_NULL_TABLE
        End Function

        Private Function jimpl_HardwareInterface_getComponent_1(ByVal jp0 As Integer) As HardwareComponentInterface Implements HardwareInterface.getComponent
            Return Me.getComponent(jp0)
        End Function

        Private Function jimpl_HardwareInterface_compareTo_2(ByVal jp0 As HardwareInterface) As Boolean Implements HardwareInterface.compareTo
            Return Me.compareTo(jp0)
        End Function

        Private Function jimpl_HardwareInterface_difference_3(ByVal jp0 As HardwareInterface) As ABHashtable Implements HardwareInterface.difference
            Return Me.difference(jp0)
        End Function
    End Class

End Namespace

