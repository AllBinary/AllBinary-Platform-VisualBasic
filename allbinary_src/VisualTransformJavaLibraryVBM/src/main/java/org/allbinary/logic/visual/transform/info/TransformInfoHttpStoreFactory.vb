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

    Public Class TransformInfoHttpStoreFactory
        Implements TransformInfoFactoryInterface
        Public Shared f_instance As TransformInfoHttpStoreFactory

        Shared Sub New()
            TransformInfoHttpStoreFactory.f_instance = New TransformInfoHttpStoreFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformInfoHttpStoreFactory
        Return TransformInfoHttpStoreFactory.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal databaseHashMap As HashMap, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext) As TransformInfoInterface
        Return New TransformInfoHttpStore(databaseHashMap, propertiesHashMap, pageContext)
        End Function

        Private Function jimpl_TransformInfoFactoryInterface_getInstance_1(ByVal jp0 As HashMap, ByVal jp1 As HashMap, ByVal jp2 As PageContext) As TransformInfoInterface Implements TransformInfoFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1, jp2)
        End Function
    End Class

End Namespace

