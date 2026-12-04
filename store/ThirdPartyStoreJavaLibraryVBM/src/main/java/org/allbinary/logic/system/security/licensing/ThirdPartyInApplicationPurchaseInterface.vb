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

    Public Interface ThirdPartyInApplicationPurchaseInterface
        Overloads Function isPurchased(ByVal lockableFeature_ As LockableFeature) As Boolean
        Overloads Sub onCreate(ByVal anyType As Object, ByVal stateObject As Object)
        Overloads Sub onDestroy()
        Overloads Sub onStart()
        Overloads Sub onActivityResult(ByVal requestCode As Integer, ByVal resultCode As Integer, ByVal dataObject As Object)
        Overloads Sub onSaveInstanceState(ByVal anyType As Object)
        Overloads Sub onStop()
        Overloads Sub requestPurchase(ByVal lockableFeature_ As LockableFeature)
        Overloads Sub requestReceipts()
        Overloads Sub add(ByVal lockableFeature_ As LockableFeature)
        Overloads Function getUserName() As String
        Overloads Function isEnabled() As Boolean
    End Interface

End Namespace

