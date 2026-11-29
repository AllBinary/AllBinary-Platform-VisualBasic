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

    Public Class ItemFactoryUnused
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal hashMap As HashMap) As TableMappingInterface
        Return CType(New Item(hashMap), TableMappingInterface)
        End Function
    

        Public Shared Overloads Function getInstance(ByVal request As HttpServletRequest) As TableMappingInterface
        Return CType(New Item(New RequestParams(request).toHashMap()), TableMappingInterface)
        End Function
    End Class

End Namespace

