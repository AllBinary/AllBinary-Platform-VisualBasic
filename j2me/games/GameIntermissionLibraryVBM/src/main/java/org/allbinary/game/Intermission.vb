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

    Public Class Intermission
        Implements IntermissionInterface
        Public f_enabled As Boolean
        Public f_timeElapsedHelper As TimeDelayHelper
        Public f_intermissionEnableListener As IntermissionEnableListenerInterface

        Private Sub jfields_Intermission()
            Me.f_timeElapsedHelper = New TimeDelayHelper(0)
            Me.f_intermissionEnableListener = NullIntermissionEnableListener.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_Intermission()
        End Sub
    

        Public Overridable Overloads Sub setListener(ByVal enableListener As IntermissionEnableListenerInterface)
        Me.f_intermissionEnableListener = enableListener
        End Sub
    

        Public Overridable Overloads Function getTimeDelayHelper() As TimeDelayHelper
        Return Me.f_timeElapsedHelper
        End Function
    

        Public Overridable Overloads Sub setEnabled(ByVal enabled As Boolean)
        Me.f_enabled = enabled
        If Me.isEnabled() Then
            Me.getTimeDelayHelper().setStartTimeTNT()
        End If
        Me.f_intermissionEnableListener.notifyIntermission(enabled)
        End Sub
    

        Public Overridable Overloads Function isEnabled() As Boolean
        Return Me.f_enabled
        End Function

        Private Function jimpl_IntermissionInterface_getTimeDelayHelper_1() As TimeDelayHelper Implements IntermissionInterface.getTimeDelayHelper
            Return Me.getTimeDelayHelper()
        End Function

        Private Function jimpl_IntermissionInterface_isEnabled_2() As Boolean Implements IntermissionInterface.isEnabled
            Return Me.isEnabled()
        End Function

        Private Sub jimpl_IntermissionInterface_setEnabled_3(ByVal jp0 As Boolean) Implements IntermissionInterface.setEnabled
            Me.setEnabled(jp0)
        End Sub

        Private Sub jimpl_IntermissionInterface_setListener_4(ByVal jp0 As IntermissionEnableListenerInterface) Implements IntermissionInterface.setListener
            Me.setListener(jp0)
        End Sub
    End Class

End Namespace

