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

    Public Class AllBinaryVibration
        Inherits AllBinaryVibrationME
        Public f_vibrator As Vibrator
        Public Shared f_VIBRATION As AllBinaryVibrationME

        Shared Sub New()
            AllBinaryVibration.f_VIBRATION = AllBinaryNoVibration.f_NO_VIBRATION
        End Sub

        Private Sub jfields_AllBinaryVibration()
            Me.f_vibrator = CType(ResourceUtil.getInstance().getContext().getSystemService(Context.f_VIBRATOR_SERVICE), Vibrator)
        End Sub
    

        Public Sub New()
            Me.jfields_AllBinaryVibration()
        End Sub
    

        Public Shared Overloads Function getInstance() As AllBinaryVibrationME
        Return AllBinaryVibration.f_VIBRATION
        End Function
    

        Public Shared Overloads Sub init()
        If GameConfigurationCentral.getInstance().f_VIBRATION.getValue().intValue() = 0 Then
            AllBinaryVibration.f_VIBRATION = AllBinaryNoVibration.f_NO_VIBRATION
        Else
            AllBinaryVibration.f_VIBRATION = New AllBinaryVibration()
        End If
        End Sub
    

        Public Overloads Overrides Sub vibrate(ByVal duration As Integer, ByVal type As Integer, ByVal volume As Integer)
        Me.f_vibrator.vibrate(CLng(duration))
        End Sub
    End Class

End Namespace

