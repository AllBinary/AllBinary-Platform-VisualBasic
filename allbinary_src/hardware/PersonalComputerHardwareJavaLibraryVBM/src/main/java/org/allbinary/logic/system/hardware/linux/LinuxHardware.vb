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

    Public Class LinuxHardware
        Implements HardwareInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_componentInterfaceVector As BasicArrayList
        Public f_videoInterfaceVector As BasicArrayList
        Public f_hardDriveControllerInterfaceVector As BasicArrayList
        Public f_cpuInterfaceVector As BasicArrayList
        Public f_usbInterfaceVector As BasicArrayList
        Public f_ethernetInterfaceVector As BasicArrayList
        Public f_multimediaInterfaceVector As BasicArrayList
        Public f_fireWireInterfaceVector As BasicArrayList
        Public f_bridgeInterfaceVector As BasicArrayList
        Public f_hardDriveInterfaceVector As BasicArrayList
        Public f_macInterfaceVector As BasicArrayList
        Public f_monitorInterfaceVector As BasicArrayList
        Public f_NAME As String
        Public f_MINHARDWARE As Integer
        Public Const f_PCIFILE As String = "/proc/pci"

        Private Sub jfields_LinuxHardware()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_NAME = "Linux Hardware Profile"
            Me.f_MINHARDWARE = 5
        End Sub
    

        Public Sub New(ByVal path As String)
            Me.jfields_LinuxHardware()
        Me.init(path)
        End Sub
    

        Public Sub New()
            Me.jfields_LinuxHardware()
        Me.init(LinuxHardware.f_PCIFILE)
        If Me.f_componentInterfaceVector.size() < Me.f_MINHARDWARE Then
            Throw JR.toThrow(New JException("Not Enough Data For A Valid License On Linux"))
        End If
        Dim cpu_ As Cpu = New Cpu()
        If cpu_ IsNot Nothing Then
            Me.f_cpuInterfaceVector.add(cpu_)
            Me.f_componentInterfaceVector.add(cpu_)
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OS) Then
            Me.f_logUtil.putF("Hardware Data: " & JR.str(JR.toString(Me)), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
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
                Me.f_logUtil.put("Hardware Data: " & JR.str(JR.toString(Me)), Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub init(ByVal lineNumberReader As LineNumberReader, ByVal filePath As String)
        Try
            Me.f_componentInterfaceVector = New BasicArrayListD()
            Me.f_videoInterfaceVector = New BasicArrayListD()
            Me.f_hardDriveControllerInterfaceVector = New BasicArrayListD()
            Me.f_cpuInterfaceVector = New BasicArrayListD()
            Me.f_usbInterfaceVector = New BasicArrayListD()
            Me.f_ethernetInterfaceVector = New BasicArrayListD()
            Me.f_multimediaInterfaceVector = New BasicArrayListD()
            Me.f_fireWireInterfaceVector = New BasicArrayListD()
            Me.f_bridgeInterfaceVector = New BasicArrayListD()
            Me.f_hardDriveInterfaceVector = New BasicArrayListD()
            Me.f_macInterfaceVector = New BasicArrayListD()
            Me.f_monitorInterfaceVector = New BasicArrayListD()
            Dim pciFile As FileReader = New FileReader(filePath)
            lineNumberReader = New LineNumberReader(pciFile)
            If lineNumberReader Is Nothing Then
                Dim fileVector As BasicArrayList = SubDirectory.getInstance().search(filePath, AbFile.createAbFile(FilePathData.getInstance().f_PATH_START))
                If Not (fileVector.isEmpty()) Then
                    Dim file_ As AbFile = CType(fileVector.[get](0), AbFile)
                    lineNumberReader = New LineNumberReader(New FileReader(file_.getPath()))
                End If
                If lineNumberReader Is Nothing Then
                    Throw JR.toThrow(New JException("No Linux File Data"))
                End If
            End If
            If lineNumberReader IsNot Nothing Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OS) Then
                    Me.f_logUtil.putF("PCI File Found", Me, Me.f_commonStrings.f_CONSTRUCTOR)
                End If
                Dim nextLine As String = lineNumberReader.readLine()
                Do While nextLine IsNot Nothing
                    If Me.isNextHardware(nextLine) Then
                        GoTo jbreak1
                    End If
                    nextLine = lineNumberReader.readLine()
                jcontinue1:
                Loop
                jbreak1:
                Do While Me.isNextHardware(nextLine)
                    Dim componentData As StringMaker = New StringMaker()
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OS) Then
                        Me.f_logUtil.putF("Found Hardware Device: " & JR.str(Me.f_componentInterfaceVector.size()), Me, Me.f_commonStrings.f_CONSTRUCTOR)
                    End If
                    componentData.append(nextLine)
                    componentData.append(CommonSeps.getInstance().f_NEW_LINE)
                    nextLine = lineNumberReader.readLine()
                    Dim componentType As String = PCComponentFactory.getInstance().getComponentType(nextLine)
                    Do While True
                        componentData.append(nextLine)
                        componentData.append(CommonSeps.getInstance().f_NEW_LINE)
                        nextLine = lineNumberReader.readLine()
                        If (nextLine Is Nothing) OrElse Me.isNextHardware(nextLine) Then
                            GoTo jbreak3
                        End If
                    jcontinue3:
                    Loop
                    jbreak3:
                    Dim componentInterface As HardwareComponentInterface = PCComponentFactory.getInstance().getInstance(componentType, JR.toString(componentData))
                    If componentInterface IsNot Nothing Then
                        Me.f_componentInterfaceVector.add(componentInterface)
                    End If
                jcontinue2:
                Loop
                jbreak2:
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_OS) Then
                    Me.f_logUtil.putF("Could not load PCI File", Me, Me.f_commonStrings.f_CONSTRUCTOR)
                End If
            End If
            lineNumberReader.close()
        Finally
            If lineNumberReader IsNot Nothing Then
            lineNumberReader.close()
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getMultimedia(ByVal index As Integer) As MediaInterface
        Return CType(Me.f_multimediaInterfaceVector.[get](index), MediaInterface)
        End Function
    

        Public Overridable Overloads Function getBridge(ByVal index As Integer) As BridgeInterface
        Return CType(Me.f_bridgeInterfaceVector.[get](index), BridgeInterface)
        End Function
    

        Public Overridable Overloads Function getCpu(ByVal index As Integer) As CpuInterface
        Return CType(Me.f_cpuInterfaceVector.[get](index), CpuInterface)
        End Function
    

        Public Overridable Overloads Function getEthernet(ByVal index As Integer) As EthernetInterface
        Return CType(Me.f_ethernetInterfaceVector.[get](index), EthernetInterface)
        End Function
    

        Public Overridable Overloads Function getFireWire(ByVal index As Integer) As FireWireInterface
        Return CType(Me.f_fireWireInterfaceVector.[get](index), FireWireInterface)
        End Function
    

        Public Overridable Overloads Function getHardDriveController(ByVal index As Integer) As HardDriveControllerInterface
        Return CType(Me.f_hardDriveControllerInterfaceVector.[get](index), HardDriveControllerInterface)
        End Function
    

        Public Overridable Overloads Function getHardDrive(ByVal index As Integer) As HardDriveInterface
        Return CType(Me.f_hardDriveInterfaceVector.[get](index), HardDriveInterface)
        End Function
    

        Public Overridable Overloads Function getMachineAccessControlAddress(ByVal index As Integer) As MachineAccessControlAddressInterface
        Return CType(Me.f_macInterfaceVector.[get](index), MachineAccessControlAddressInterface)
        End Function
    

        Public Overridable Overloads Function getMonitor(ByVal index As Integer) As MonitorInterface
        Return CType(Me.f_monitorInterfaceVector.[get](index), MonitorInterface)
        End Function
    

        Public Overridable Overloads Function getUsb(ByVal index As Integer) As UsbInterface
        Return CType(Me.f_usbInterfaceVector.[get](index), UsbInterface)
        End Function
    

        Public Overridable Overloads Function getVideo(ByVal index As Integer) As VideoInterface
        Return CType(Me.f_videoInterfaceVector.[get](index), VideoInterface)
        End Function
    

        Public Overridable Overloads Function getComponent(ByVal index As Integer) As HardwareComponentInterface
        Return CType(Me.f_componentInterfaceVector.[get](index), HardwareComponentInterface)
        End Function
    

        Public Overrides Function ToString() As String
        Dim hardwareBuffer As StringMaker = New StringMaker()
        Dim size As Integer = Me.f_componentInterfaceVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim componentInterface As HardwareComponentInterface = CType(Me.f_componentInterfaceVector.[get](index), HardwareComponentInterface)
            hardwareBuffer.append("Component ")
            hardwareBuffer.appendint(index)
            hardwareBuffer.append((": " & ChrW(10) & ""))
            hardwareBuffer.append(JR.toString(componentInterface))
            hardwareBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return JR.toString(hardwareBuffer)
        End Function
    

        Public Overridable Overloads Function compareTo(ByVal hardwareInterface_ As HardwareInterface) As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function difference(ByVal hardwareInterface_ As HardwareInterface) As ABHashtable
        Return StdUtil.getInstance().f_NULL_TABLE
        End Function
    

        Public Overridable Overloads Function isNextHardware(ByVal nextLine As String) As Boolean
        If nextLine IsNot Nothing Then
            Dim index As Integer = JString.indexOf(nextLine, "Bus")
            If (index >= 0) AndAlso (index < 4) Then
                Return True
            End If
        End If
        Return False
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

