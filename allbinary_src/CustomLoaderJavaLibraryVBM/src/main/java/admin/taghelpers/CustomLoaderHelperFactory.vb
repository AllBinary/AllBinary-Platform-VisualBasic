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

    Public Class CustomLoaderHelperFactory
        Implements TagHelperFactoryInterface
        Public Const f_CLASSNAME As String = "admin.taghelpers.CustomLoaderHelper"
        Public Const f_FACTORYNAME As String = "CustomLoaderHelperFactory"
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal hashMap As HashMap, ByVal pageContext As PageContext) As Object
        Dim abeClientInformation_ As AbeClientInformationInterface = ServiceClientInformationInterfaceFactory.getInstance()
        Return HelperFactory.getInstance(abeClientInformation_, CustomLoaderHelperFactory.f_FACTORYNAME, CustomLoaderHelperFactory.f_CLASSNAME, hashMap, pageContext)
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation_ As AbeClientInformationInterface) As Object
        Return HelperFactory.getInstance(abeClientInformation_, CustomLoaderHelperFactory.f_FACTORYNAME, CustomLoaderHelperFactory.f_CLASSNAME)
        End Function

        Private Function jimpl_TagHelperFactoryInterface_getInstance_1(ByVal jp0 As HashMap, ByVal jp1 As PageContext) As Object Implements TagHelperFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1)
        End Function
    End Class

End Namespace

