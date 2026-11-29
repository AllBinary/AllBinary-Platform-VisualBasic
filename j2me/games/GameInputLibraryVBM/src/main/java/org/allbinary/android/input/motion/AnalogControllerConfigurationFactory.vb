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

    Public Class AnalogControllerConfigurationFactory
        Public f_SCALE_FACTOR As Integer
        Public f_SCALE_VALUE As Integer
        Public f_available As Boolean
        Public f_analogControllerConfigurationEvent As AnalogControllerConfigurationEvent
        Public Shared f_instance As AnalogControllerConfigurationFactory

        Shared Sub New()
            AnalogControllerConfigurationFactory.f_instance = New AnalogControllerConfigurationFactory()
        End Sub

        Private Sub jfields_AnalogControllerConfigurationFactory()
            Me.f_SCALE_FACTOR = ScaleFactorFactory.getInstance().f_DEFAULT_SCALE_FACTOR
            Me.f_SCALE_VALUE = ScaleFactorFactory.getInstance().f_DEFAULT_SCALE_VALUE
            Me.f_analogControllerConfigurationEvent = New AnalogControllerConfigurationEvent(Me)
        End Sub
    

        Public Shared Overloads Function getInstance() As AnalogControllerConfigurationFactory
        Return AnalogControllerConfigurationFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AnalogControllerConfigurationFactory()
        End Sub
    

        Public Overridable Overloads Function isAvailable() As Boolean
        Return Me.f_available
        End Function
    

        Public Overridable Overloads Sub setAvailable(ByVal available As Boolean)
        Me.f_available = available
        AnalogControllerConfigurationEventHandler.getInstance().fireEvent(Me.f_analogControllerConfigurationEvent)
        End Sub
    End Class

End Namespace

