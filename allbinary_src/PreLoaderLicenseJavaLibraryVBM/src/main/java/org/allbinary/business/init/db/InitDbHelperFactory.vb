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

    Public Class InitDbHelperFactory
        Public Const f_CLASSNAME As String = "org.allbinary.business.installer.InitDbCrypted"
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal databaseConnectionInfoInterface_ As DatabaseConnectionInfoInterface) As Object
        Dim params As Object() = New Object((1) - 1) {}
        Dim classes As String() = New String((1) - 1) {}
        classes(0) = "DatabaseConnectionInfoInterface"
        params(0) = CObj(databaseConnectionInfoInterface_)
        Dim anyType As Object = AbeFactory.getInstance().getInstance(abeClientInformation, InitDbHelperFactory.f_CLASSNAME, classes, params)
        Return anyType
        End Function
    

        Public Shared Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface) As Object
        Dim anyType As Object = AbeFactory.getInstance().getInstance(abeClientInformation, InitDbHelperFactory.f_CLASSNAME, Nothing, Nothing)
        Return anyType
        End Function
    End Class

End Namespace

