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

    Public Class NullIntermissionEnableListener
        Implements IntermissionEnableListenerInterface
        Public Shared f_SINGLETON As IntermissionEnableListenerInterface

        Shared Sub New()
            NullIntermissionEnableListener.f_SINGLETON = New NullIntermissionEnableListener()
        End Sub
    

        Public Shared Overloads Function getInstance() As IntermissionEnableListenerInterface
        Return NullIntermissionEnableListener.f_SINGLETON
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub notifyIntermission(ByVal enable As Boolean)
        End Sub

        Private Sub jimpl_IntermissionEnableListenerInterface_notifyIntermission_1(ByVal jp0 As Boolean) Implements IntermissionEnableListenerInterface.notifyIntermission
            Me.notifyIntermission(jp0)
        End Sub
    End Class

End Namespace

