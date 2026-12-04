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

    Public Class GenericOperatingSystem
        Implements OperatingSystemInterface
        Public f_osName As String
        Public f_osArch As String
        Public f_osVersion As String
        Public f_characterSet As CharacterSet
        Public f_scalable As Boolean

        Private Sub jfields_GenericOperatingSystem()
            Me.f_characterSet = New CharacterSet()
            Me.f_scalable = False
        End Sub
    

        Public Sub New()
            Me.jfields_GenericOperatingSystem()
        Dim systemProperties_ As SystemProperties = SystemProperties.getInstance()
        Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
        Dim EMPTY_STRING As String = StringUtil.getInstance().f_EMPTY_STRING
        If stringValidationUtil_.isEmpty(systemProperties_.getName()) Then
            Me.f_osName = EMPTY_STRING
        Else
            Me.f_osName = systemProperties_.getName()
        End If
        If stringValidationUtil_.isEmpty(systemProperties_.getArch()) Then
            Me.f_osArch = EMPTY_STRING
        Else
            Me.f_osArch = systemProperties_.getArch()
        End If
        If stringValidationUtil_.isEmpty(systemProperties_.getVersion()) Then
            Me.f_osVersion = EMPTY_STRING
        Else
            Me.f_osVersion = systemProperties_.getVersion()
        End If
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_osName
        End Function
    

        Public Overridable Overloads Function getVersion() As String
        Return Me.f_osVersion
        End Function
    

        Public Overridable Overloads Function getArch() As String
        Return Me.f_osArch
        End Function
    

        Public Overridable Overloads Function getCharacterSet() As CharacterSet
        Return Me.f_characterSet
        End Function
    

        Public Overridable Overloads Function isOverScan() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Function getOverScanXPercent() As Integer
        Return 100
        End Function
    

        Public Overridable Overloads Function getOverScanYPercent() As Integer
        Return 100
        End Function
    

        Public Overridable Overloads Function isScalable() As Boolean
        Return Me.f_scalable
        End Function
    

        Public Overridable Overloads Function isAutoHide() As Boolean
        Return False
        End Function
    

        Public Overrides Function ToString() As String
        Dim NEW_LINE As String = CommonSeps.getInstance().f_NEW_LINE
        Dim osBuffer As StringMaker = New StringMaker()
        osBuffer.append(("Operating System Info: " & ChrW(10) & ""))
        osBuffer.append(Me.getName())
        osBuffer.append(NEW_LINE)
        osBuffer.append(Me.getArch())
        osBuffer.append(NEW_LINE)
        osBuffer.append(Me.getVersion())
        osBuffer.append(NEW_LINE)
        osBuffer.append(StringUtil.getInstance().toString(Me.getCharacterSet()))
        osBuffer.append(NEW_LINE)
        Return JR.toString(osBuffer)
        End Function

        Private Function jimpl_OperatingSystemInterface_getName_1() As String Implements OperatingSystemInterface.getName
            Return Me.getName()
        End Function

        Private Function jimpl_OperatingSystemInterface_getVersion_2() As String Implements OperatingSystemInterface.getVersion
            Return Me.getVersion()
        End Function

        Private Function jimpl_OperatingSystemInterface_getArch_3() As String Implements OperatingSystemInterface.getArch
            Return Me.getArch()
        End Function

        Private Function jimpl_OperatingSystemInterface_getCharacterSet_4() As CharacterSet Implements OperatingSystemInterface.getCharacterSet
            Return Me.getCharacterSet()
        End Function

        Private Function jimpl_OperatingSystemInterface_isOverScan_5() As Boolean Implements OperatingSystemInterface.isOverScan
            Return Me.isOverScan()
        End Function

        Private Function jimpl_OperatingSystemInterface_getOverScanXPercent_6() As Integer Implements OperatingSystemInterface.getOverScanXPercent
            Return Me.getOverScanXPercent()
        End Function

        Private Function jimpl_OperatingSystemInterface_getOverScanYPercent_7() As Integer Implements OperatingSystemInterface.getOverScanYPercent
            Return Me.getOverScanYPercent()
        End Function

        Private Function jimpl_OperatingSystemInterface_isScalable_8() As Boolean Implements OperatingSystemInterface.isScalable
            Return Me.isScalable()
        End Function

        Private Function jimpl_OperatingSystemInterface_isAutoHide_9() As Boolean Implements OperatingSystemInterface.isAutoHide
            Return Me.isAutoHide()
        End Function
    End Class

End Namespace

