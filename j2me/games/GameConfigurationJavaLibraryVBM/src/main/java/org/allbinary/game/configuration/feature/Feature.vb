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

    Public Class Feature
        Public f_name As String
        Public Shared f_hashtable As ABHashtable

        Shared Sub New()
            Feature.f_hashtable = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Sub New(ByVal name As String)
        Me.f_name = name
        Feature.add(name, Me)
        ChangedGameFeatureListener.getInstance().add(Me)
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal name As String) As Feature
        Return CType(Feature.f_hashtable.[get](name), Feature)
        End Function
    

        Public Shared Overloads Sub add(ByVal name As String, ByVal gameFeature As Feature)
        Feature.f_hashtable.put(name, gameFeature)
        End Sub
    

        Public Overrides Function ToString() As String
        Return Me.getName()
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    End Class

End Namespace

