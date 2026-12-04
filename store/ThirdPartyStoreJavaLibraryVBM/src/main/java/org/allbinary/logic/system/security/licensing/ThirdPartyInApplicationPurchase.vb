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

    Public Class ThirdPartyInApplicationPurchase
        Implements ThirdPartyInApplicationPurchaseInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function isPurchased(ByVal lockableFeature_ As LockableFeature) As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub onCreate(ByVal anyType As Object, ByVal stateObject As Object)
        End Sub
    

        Public Overridable Overloads Sub onDestroy()
        End Sub
    

        Public Overridable Overloads Sub onStart()
        End Sub
    

        Public Overridable Overloads Sub onActivityResult(ByVal requestCode As Integer, ByVal resultCode As Integer, ByVal dataObject As Object)
        End Sub
    

        Public Overridable Overloads Sub onSaveInstanceState(ByVal anyType As Object)
        End Sub
    

        Public Overridable Overloads Sub onStop()
        End Sub
    

        Public Overridable Overloads Sub requestPurchase(ByVal lockableFeature_ As LockableFeature)
        End Sub
    

        Public Overridable Overloads Sub requestReceipts()
        End Sub
    

        Public Overridable Overloads Sub add(ByVal lockableFeature_ As LockableFeature)
        End Sub
    

        Public Overridable Overloads Function getUserName() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function isEnabled() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub requestProducts()
        End Sub

        Private Function jimpl_ThirdPartyInApplicationPurchaseInterface_isPurchased_1(ByVal jp0 As LockableFeature) As Boolean Implements ThirdPartyInApplicationPurchaseInterface.isPurchased
            Return Me.isPurchased(jp0)
        End Function

        Private Sub jimpl_ThirdPartyInApplicationPurchaseInterface_onCreate_2(ByVal jp0 As Object, ByVal jp1 As Object) Implements ThirdPartyInApplicationPurchaseInterface.onCreate
            Me.onCreate(jp0, jp1)
        End Sub

        Private Sub jimpl_ThirdPartyInApplicationPurchaseInterface_onDestroy_3() Implements ThirdPartyInApplicationPurchaseInterface.onDestroy
            Me.onDestroy()
        End Sub

        Private Sub jimpl_ThirdPartyInApplicationPurchaseInterface_onStart_4() Implements ThirdPartyInApplicationPurchaseInterface.onStart
            Me.onStart()
        End Sub

        Private Sub jimpl_ThirdPartyInApplicationPurchaseInterface_onActivityResult_5(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Object) Implements ThirdPartyInApplicationPurchaseInterface.onActivityResult
            Me.onActivityResult(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_ThirdPartyInApplicationPurchaseInterface_onSaveInstanceState_6(ByVal jp0 As Object) Implements ThirdPartyInApplicationPurchaseInterface.onSaveInstanceState
            Me.onSaveInstanceState(jp0)
        End Sub

        Private Sub jimpl_ThirdPartyInApplicationPurchaseInterface_onStop_7() Implements ThirdPartyInApplicationPurchaseInterface.onStop
            Me.onStop()
        End Sub

        Private Sub jimpl_ThirdPartyInApplicationPurchaseInterface_requestPurchase_8(ByVal jp0 As LockableFeature) Implements ThirdPartyInApplicationPurchaseInterface.requestPurchase
            Me.requestPurchase(jp0)
        End Sub

        Private Sub jimpl_ThirdPartyInApplicationPurchaseInterface_requestReceipts_9() Implements ThirdPartyInApplicationPurchaseInterface.requestReceipts
            Me.requestReceipts()
        End Sub

        Private Sub jimpl_ThirdPartyInApplicationPurchaseInterface_add_10(ByVal jp0 As LockableFeature) Implements ThirdPartyInApplicationPurchaseInterface.add
            Me.add(jp0)
        End Sub

        Private Function jimpl_ThirdPartyInApplicationPurchaseInterface_getUserName_11() As String Implements ThirdPartyInApplicationPurchaseInterface.getUserName
            Return Me.getUserName()
        End Function

        Private Function jimpl_ThirdPartyInApplicationPurchaseInterface_isEnabled_12() As Boolean Implements ThirdPartyInApplicationPurchaseInterface.isEnabled
            Return Me.isEnabled()
        End Function
    End Class

End Namespace

