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

    Public Interface PaymentTransactionInterfaceFactoryInterface
        Overloads Function getInstance(ByVal orderHistory As OrderHistory) As PaymentTransactionInterface
        Overloads Function getSaleTransaction(ByVal tenderType As TenderType) As PaymentTransactionInterface
        Overloads Function getCreditTransaction(ByVal tenderType As TenderType) As PaymentTransactionInterface
        Overloads Function getAuthorizationTransaction(ByVal tenderType As TenderType) As PaymentTransactionInterface
        Overloads Function getCaptureDelayedTransaction(ByVal tenderType As TenderType) As PaymentTransactionInterface
        Overloads Function getVoidTransaction(ByVal tenderType As TenderType) As PaymentTransactionInterface
        Overloads Function getInquiryTransaction(ByVal tenderType As TenderType) As PaymentTransactionInterface
    End Interface

End Namespace

