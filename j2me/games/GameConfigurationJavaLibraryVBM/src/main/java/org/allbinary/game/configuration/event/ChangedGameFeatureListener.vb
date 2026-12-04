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

    Public Class ChangedGameFeatureListener
        Inherits BaseChangedGameFeatureListener
        Public Shared f_gameFeatureListener As ChangedGameFeatureListener

        Shared Sub New()
            ChangedGameFeatureListener.f_gameFeatureListener = New ChangedGameFeatureListener()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ChangedGameFeatureListener
        Return ChangedGameFeatureListener.f_gameFeatureListener
        End Function
    

        Public Overridable Overloads Function isChangedGameConfiguration(ByVal gameConfiguration_ As GameConfiguration) As Boolean
        Return Me.f_list.contains(gameConfiguration_)
        End Function
    End Class

End Namespace

