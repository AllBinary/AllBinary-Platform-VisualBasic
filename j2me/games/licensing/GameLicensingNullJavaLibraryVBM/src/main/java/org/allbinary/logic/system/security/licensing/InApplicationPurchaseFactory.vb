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

    Public Class InApplicationPurchaseFactory
        Public Shared f_instance As InApplicationPurchaseFactory

        Shared Sub New()
            InApplicationPurchaseFactory.f_instance = New InApplicationPurchaseFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As InApplicationPurchaseFactory
        Return InApplicationPurchaseFactory.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal anyType As Object, ByVal stateObject As Object)
        End Sub
    

        Public Overridable Overloads Sub onCreate(ByVal anyType As Object, ByVal stateObject As Object)
        End Sub
    

        Public Overridable Overloads Sub onStart()
        End Sub
    

        Public Overridable Overloads Sub onResult(ByVal requestCode As Integer, ByVal resultCode As Integer, ByVal data As Object)
        End Sub
    

        Public Overridable Overloads Sub onSaveState(ByVal anyType As Object)
        End Sub
    

        Public Overridable Overloads Sub onStop()
        End Sub
    

        Public Overridable Overloads Sub onDestroy()
        End Sub
    

        Public Overridable Overloads Sub purchase(ByVal lockableFeature_ As LockableFeature)
        End Sub
    

        Public Overridable Overloads Function isPurchased(ByVal lockableFeature_ As LockableFeature) As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub add(ByVal lockableFeature_ As LockableFeature)
        End Sub
    

        Public Overridable Overloads Function getUserName() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function isEnabled() As Boolean
        Return False
        End Function
    End Class

End Namespace

