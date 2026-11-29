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

    Public Class AutomaticCacheInterfaceFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal cacheableInterfaceFactoryInterface As CacheableInterfaceFactoryInterface, ByVal cacheType As CacheType, ByVal cachePolicy As CachePolicy) As AutomaticCacheInterface
        Throw JR.toThrow(New JException("No such " & JR.str(JR.toString(cacheType))))
        End Function
    End Class

End Namespace

