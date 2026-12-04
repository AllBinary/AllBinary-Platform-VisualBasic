' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2007 AllBinary 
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

    Public Class PoolType
        Public f_cacheType As CacheType
    

        Public Sub New(ByVal cacheType_ As CacheType)
        Me.f_cacheType = cacheType_
        End Sub
    

        Public Overridable Overloads Function getCacheType() As CacheType
        Return Me.f_cacheType
        End Function
    

        Public Overrides Function ToString() As String
        Dim POOL_TYPE As String = "PoolType: "
        Return JR.str(POOL_TYPE) & JR.str(JR.toString(Me.getCacheType()))
        End Function
    End Class

End Namespace

