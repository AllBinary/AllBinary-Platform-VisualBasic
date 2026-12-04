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

    Public Class PoolInterfaceFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal cacheableInterfaceFactoryInterface_ As CacheableInterfaceFactoryInterface, ByVal poolType_ As PoolType, ByVal cachePolicy_ As CachePolicy) As PoolInterface
        Throw JR.toThrow(New JException("No Such PoolType: " & JR.str(JR.toString(poolType_))))
        End Function
    End Class

End Namespace

