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

    Public Interface CategoryFactoryInterface
        Overloads Function getRootInstance() As CategoryInterface
        Overloads Function getRootInstance(ByVal categoryPath As AbPath) As CategoryInterface
        Overloads Function getRootInstanceFromNode(ByVal node_ As Node) As CategoryInterface
        Overloads Function getInstance(ByVal rootCategoryInterface As CategoryInterface, ByVal parentCategoryInterface As CategoryInterface, ByVal name As String) As CategoryInterface
        Overloads Function getInstance(ByVal rootCategoryInterface As CategoryInterface, ByVal parentCategoryInterface As CategoryInterface, ByVal node_ As Node) As CategoryInterface
        Overloads Function getInstance(ByVal rootCategoryInterface As CategoryInterface, ByVal parentCategoryInterface As CategoryInterface, ByVal categoryPropertiesHashMap As HashMap) As CategoryInterface
    End Interface

End Namespace

