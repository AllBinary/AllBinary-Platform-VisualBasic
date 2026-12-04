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

    Public Class OnDemandResources
        Public f_logUtil As LogUtil
        Public Shared f_NULL_ON_DEMAND_RESOURCES As OnDemandResources

        Shared Sub New()
            OnDemandResources.f_NULL_ON_DEMAND_RESOURCES = New OnDemandResources()
        End Sub

        Private Sub jfields_OnDemandResources()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_OnDemandResources()
        End Sub
    

        Public Overridable Overloads Sub waitFor()
        End Sub
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Overridable Overloads Function initAt(ByVal imageCache_ As ImageCache, ByVal resourceAnimationInterfaceFactoryInterfaceFactory As BaseResourceAnimationInterfaceFactoryInterfaceFactory, ByVal portion As Integer, ByVal loadingString As String, ByVal index As Integer) As Integer
        Return 0
        End Function
    End Class

End Namespace

